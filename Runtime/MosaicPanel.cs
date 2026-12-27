using UnityEngine;
using UnityEngine.Events;

namespace AllInmates.Coop
{
    public sealed class MosaicPanel : MonoBehaviour
    {
        [SerializeField] private int[] order = { 1, 2, 3, 4 };
        [SerializeField] private UnityEvent onOpened = new UnityEvent();
        [SerializeField] private UnityEvent onWrongTile = new UnityEvent();
        private CellRound round;

        private void Awake() => round = new CellRound(1, order);

        public void Press(int tile)
        {
            var result = round.Press(0, tile);
            if (result == Step.Opened) onOpened.Invoke();
            else if (result == Step.Reset) onWrongTile.Invoke();
        }
    }
}
