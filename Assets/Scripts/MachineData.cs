using System;

[Serializable] public class Axis { public float min_position, max_position, current_position; public string units; }
[Serializable] public class Axes { public Axis x, y, z, a, c; }
[Serializable] public class Spindle { public float position, speed; public string units; }
[Serializable] public class ToolChanger { public int current_tool; public string position; }
[Serializable] public class WorkpieceZero { public float x, y, z; }

[Serializable]
public class CncMachine
{
    public string machine_id, model, timestamp, status;
    public Axes axes;
    public Spindle spindle;
    public ToolChanger tool_changer;
    public WorkpieceZero workpiece_zero;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}

[Serializable] public class MachineRoot { public CncMachine cnc_machine; }




