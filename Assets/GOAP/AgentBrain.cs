using UnityEngine;
using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Runtime;


namespace GoapGettingStarted.Behaviours
{
    public class AgentBrain : MonoBehaviour
    {

        private AgentBehaviour agent;
        private GoapActionProvider provider;
        private GoapBehaviour goap;

        private void Awake()
        {
            goap = FindFirstObjectByType<GoapBehaviour>();
            agent = GetComponent<AgentBehaviour>();
            provider = GetComponent<GoapActionProvider>();

            // This only applies to the code demo
            if (provider.AgentTypeBehaviour == null)
                provider.AgentType = goap.GetAgentType("ScriptDemoAgent");
        }


        private void Start()
        {
            provider.RequestGoal<IdleGoal>();
        }


    }
}

