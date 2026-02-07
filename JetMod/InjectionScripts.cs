using UnityEngine;
using DG.Tweening;

class InjectionScripts
{
    public class interactCannopy : Trigger
    {
        private GameObject cannopy = Mig_29.cannopy;
        private Vector3 rotationAmount = new Vector3(-30, 0, 0);
        private bool isOpen = false;
        private float duration = 1.0f;
        private Vector3 closedRotation;

        protected override void Start()
        {
            base.Start();
            Debug.Log($"interactCannopy ✔️ script loaded | on GameObject '{this.name}'");

            if (cannopy != null)
                closedRotation = cannopy.transform.localEulerAngles;
        }


        protected override void Awake()
        {
            base.Awake();
            m_DefaultAction = TriggerAction.TYPE.Open;
        }

        public override void OnExecute(TriggerAction.TYPE action)
        {
            base.OnExecute(action);

            if (cannopy != null)
            {
                Vector3 targetRotation = isOpen
                    ? closedRotation
                    : closedRotation + rotationAmount;

                cannopy.transform.DOLocalRotate(targetRotation, duration, RotateMode.Fast);
                isOpen = !isOpen;
            }
        }


        public override string GetTriggerInfoLocalized()
        {
            return "Open Cannopy";
        }
    }

    public class SeatInteractionTrigger : Trigger
    {
        private Seat seat;
    
        protected override void Start()
        {
            base.Start();

            GameObject obj = Mig_29.obj;

            GameObject seatGO = obj.findNested("Seat");
            if (seatGO != null)
            {
                seat = seatGO.GetComponent<Seat>();
                if (seat == null)
                {
                    seat = seatGO.AddComponent<Seat>();
                    Debug.Log("✅ Seat component added.");
                }

                // Assign position helper
                Transform helper = obj.findNested("PositionHelper").transform;
                if (helper != null)
                {
                    seat.m_PositionHelper = helper;
                    Debug.Log("✅ PositionHelper assigned.");
                }
                else
                {
                    Debug.LogWarning("⚠️ PositionHelper not found — required for sitting pose.");
                }
            }
            else
            {
                Debug.LogError("❌ Seat GameObject not found.");
            }

            m_DefaultAction = TriggerAction.TYPE.UseHold;


            Debug.Log($"Seat: {seat}");
            Debug.Log($"Seat.m_PositionHelper: {seat.m_PositionHelper}");
            Debug.Log($"SittingController.Get(): {SittingController.Get()}");
            Debug.Log($"P2PSession.Instance.LocalPeer: {P2PSession.Instance?.LocalPeer}");
        }

        public override void OnExecute(TriggerAction.TYPE action)
        {
            base.OnExecute(action);

            if (seat == null)
            {
                Debug.LogError("❌ Seat reference missing.");
                return;
            }

            if (!seat.m_Occupied)
            {
                short ownerID = (short)P2PSession.Instance.LocalPeer.GetHostId();
                seat.Occupy(ownerID);  // This handles seating + animation
                Debug.Log("✅ Seat occupied.");
            }
            else
            {
                Debug.Log("🚫 Seat already occupied.");
            }
        }

        public override string GetTriggerInfoLocalized()
        {
            return seat != null && seat.m_Occupied ? "Stand Up" : "Mount Seat";
        }
    }
}