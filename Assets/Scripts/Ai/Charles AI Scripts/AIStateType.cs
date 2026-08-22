using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum stateType { notAI, driving, drivingPlusShooting, crashing, respawning, raceStart }

// The two states that will be controlled by the AI independently will be driving & drivingPlusShooting. Anything else is determined by states outside of each AI's control.