using UnityEngine;

namespace Doppelganger.Level
{
    /// <summary>
    /// 공유 그래프와 비주얼 프로필로 테스트 방의 바닥, 벽, 시작 지점, 출구 영역을 만든다.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class RoomBuilder : MonoBehaviour
    {
        [SerializeField] RoomGraphDefinition graph;
        [SerializeField] RoomVisualProfile visual;
        [SerializeField] Transform player;

        public RoomGraphDefinition Graph => graph;
        public ExitZone Exit { get; private set; }

        void Awake()
        {
            if (!Application.isPlaying)
                return;

            Build();
            PlacePlayerAtEntrance();
        }

        public void Configure(RoomGraphDefinition roomGraph, RoomVisualProfile roomVisual, Transform playerBody)
        {
            graph = roomGraph;
            visual = roomVisual;
            player = playerBody;
        }

        public void Build()
        {
            ClearChildren();
            Exit = null;

            if (graph == null || visual == null)
                return;

            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                if (!graph.TryGetPosition(link.A, out Vector3 a) || !graph.TryGetPosition(link.B, out Vector3 b))
                    continue;

                BuildCorridor(link.A, link.B, a, b);
            }

            BuildEndCaps();
            BuildExitZone();
        }

        void BuildCorridor(RoomNodeId idA, RoomNodeId idB, Vector3 a, Vector3 b)
        {
            Vector3 delta = b - a;
            float length = delta.magnitude;
            if (length < 0.01f)
                return;

            Vector3 direction = delta / length;
            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
            Vector3 right = rotation * Vector3.right;
            Vector3 midpoint = (a + b) * 0.5f;

            CreateBox(
                midpoint + Vector3.down * (visual.FloorThickness * 0.5f),
                new Vector3(visual.CorridorWidth, visual.FloorThickness, length),
                rotation,
                visual.FloorMaterial,
                "Floor");

            BuildSideWall(idA, idB, a, b, direction, right);
            BuildSideWall(idA, idB, a, b, direction, -right);
        }

        void BuildSideWall(
            RoomNodeId idA,
            RoomNodeId idB,
            Vector3 a,
            Vector3 b,
            Vector3 direction,
            Vector3 side)
        {
            float halfWidth = visual.CorridorWidth * 0.5f;
            float startInset = HasOpening(idA, side) ? halfWidth : -halfWidth;
            float endInset = HasOpening(idB, side) ? halfWidth : -halfWidth;
            Vector3 start = a + direction * startInset;
            Vector3 end = b - direction * endInset;
            float wallLength = Vector3.Distance(start, end);
            if (wallLength < 0.05f)
                return;

            Vector3 midpoint = (start + end) * 0.5f;
            midpoint += side * (halfWidth + visual.WallThickness * 0.5f);
            midpoint.y = visual.WallHeight * 0.5f;

            CreateBox(
                midpoint,
                new Vector3(visual.WallThickness, visual.WallHeight, wallLength),
                Quaternion.LookRotation(direction, Vector3.up),
                visual.WallMaterial,
                "Wall");
        }

        void BuildEndCaps()
        {
            for (int i = 0; i < graph.Nodes.Count; i++)
            {
                RoomNodeId id = graph.Nodes[i].Id;
                if (CountLinks(id) != 1 || !TryGetOnlyNeighbor(id, out RoomNodeId neighbor))
                    continue;

                if (!graph.TryGetPosition(id, out Vector3 position) || !graph.TryGetPosition(neighbor, out Vector3 neighborPosition))
                    continue;

                Vector3 outward = (position - neighborPosition).normalized;
                float reach = visual.CorridorWidth * 0.5f + visual.WallThickness * 0.5f;
                Vector3 capPosition = position + outward * reach;
                capPosition.y = visual.WallHeight * 0.5f;

                CreateBox(
                    capPosition,
                    new Vector3(visual.CorridorWidth + visual.WallThickness * 2f, visual.WallHeight, visual.WallThickness),
                    Quaternion.LookRotation(outward, Vector3.up),
                    visual.WallMaterial,
                    "WallCap");
            }
        }

        void BuildExitZone()
        {
            if (!graph.TryGetPosition(RoomNodeId.Exit, out Vector3 exit))
                return;

            var zoneObject = new GameObject("ExitZone");
            zoneObject.transform.SetParent(transform, false);
            zoneObject.transform.position = exit;

            var sphere = zoneObject.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = graph.NodeRadius;
            Exit = zoneObject.AddComponent<ExitZone>();
        }

        public void PlacePlayerAtEntrance()
        {
            if (player == null || !graph.TryGetPosition(RoomNodeId.Entrance, out Vector3 entrance))
                return;

            var controller = player.GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;

            player.position = entrance;
            if (TryGetOnlyNeighbor(RoomNodeId.Entrance, out RoomNodeId next)
                && graph.TryGetPosition(next, out Vector3 nextPosition))
            {
                Vector3 facing = nextPosition - entrance;
                facing.y = 0f;
                if (facing.sqrMagnitude > 0.01f)
                    player.rotation = Quaternion.LookRotation(facing, Vector3.up);
            }

            if (controller != null)
                controller.enabled = true;

            // 캐릭터 컨트롤러는 트리거를 받으려면 키네마틱 리지드바디가 필요하다.
            var body = player.GetComponent<Rigidbody>();
            if (body == null)
                body = player.gameObject.AddComponent<Rigidbody>();

            body.isKinematic = true;
            body.useGravity = false;
        }

        bool HasOpening(RoomNodeId id, Vector3 side)
        {
            Vector3 direction = side.normalized;
            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                RoomNodeId other;
                if (link.A == id)
                    other = link.B;
                else if (link.B == id)
                    other = link.A;
                else
                    continue;

                if (!graph.TryGetPosition(id, out Vector3 from) || !graph.TryGetPosition(other, out Vector3 to))
                    continue;

                if (Vector3.Dot((to - from).normalized, direction) > 0.9f)
                    return true;
            }

            return false;
        }

        int CountLinks(RoomNodeId id)
        {
            int count = 0;
            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                if (link.A == id || link.B == id)
                    count++;
            }

            return count;
        }

        bool TryGetOnlyNeighbor(RoomNodeId id, out RoomNodeId neighbor)
        {
            neighbor = default;
            int found = 0;
            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                if (link.A == id)
                {
                    neighbor = link.B;
                    found++;
                }
                else if (link.B == id)
                {
                    neighbor = link.A;
                    found++;
                }
            }

            return found == 1;
        }

        void CreateBox(Vector3 position, Vector3 size, Quaternion rotation, Material material, string objectName)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = objectName;
            box.transform.SetParent(transform, false);
            box.transform.SetPositionAndRotation(position, rotation);
            box.transform.localScale = size;

            var renderer = box.GetComponent<MeshRenderer>();
            if (material != null)
                renderer.sharedMaterial = material;
        }

        void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;
                if (Application.isPlaying)
                    Destroy(child);
                else
                    DestroyImmediate(child);
            }
        }

        void OnDrawGizmos()
        {
            if (graph == null)
                return;

            Gizmos.color = new Color(0.3f, 0.8f, 1f, 1f);
            for (int i = 0; i < graph.Links.Count; i++)
            {
                RoomLink link = graph.Links[i];
                if (!graph.TryGetPosition(link.A, out Vector3 a) || !graph.TryGetPosition(link.B, out Vector3 b))
                    continue;

                Gizmos.DrawLine(a + Vector3.up * 0.05f, b + Vector3.up * 0.05f);
            }
        }
    }
}
