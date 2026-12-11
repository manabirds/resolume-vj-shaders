/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Steel Monoliths and Industrial Laser Trusses",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "pillarCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    // Sliding monolithic blast gates
    float slide = (0.5 + 0.5 * sin(t)) * gateOpening;
    vec2 leftGateUV = uv - vec2(-0.4 - slide, 0.0);
    vec2 rightGateUV = uv - vec2(0.4 + slide, 0.0);

    float dLeft = sdBox(leftGateUV, vec2(0.3, 0.85));
    float dRight = sdBox(rightGateUV, vec2(0.3, 0.85));
    float dGates = min(dLeft, dRight);

    // 2.5D Lighting & Heavy Metal Shading
    vec3 lightPos = vec3(loopCirc.x * 1.5, 0.5, 1.2);
    vec3 surfaceNormal = normalize(vec3(-uv * 0.8, 0.8));
    if (dGates < 0.0) {
        surfaceNormal = normalize(vec3(uv.x > 0.0 ? 0.35 : -0.35, 0.0, 0.9));
    }
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);

    float diff = max(dot(surfaceNormal, lightDir), 0.0);
    float spec = pow(max(dot(surfaceNormal, halfVec), 0.0), 24.0) * specularPower;

    // Structural Horizontal Slots & Industrial Ribs
    float rib = sin(uv.y * 35.0) * 0.5 + 0.5;
    float platePattern = smoothstep(0.4, 0.5, rib) * 0.25;
    vec3 steel = vec3(0.2, 0.22, 0.25) * (diff * 0.7 + platePattern + 0.25) + vec3(spec * 0.8);

    float gateMask = 1.0 - smoothstep(0.0, 0.01, dGates);

    // Laser Trusses in the background gap
    float laserY = sin(t * 3.0 + uv.x * 4.0) * 0.4;
    float laserBeam = 0.005 / (abs(uv.y - laserY) + 0.006) * (1.0 + beat * 1.5);
    float vLasers = pow(abs(cos(uv.x * pillarCount * 3.1415926)), 32.0) * 1.2;

    vec3 lCol = laserColor.rgb;
    if (hueShift > 0.001) {
        lCol = fract(lCol + hueShift);
    }

    vec3 bgLaser = lCol * (laserBeam + vLasers * 0.7) * (0.8 + 0.5 * audioMed);
    vec3 gateBevel = vec3(0.8, 0.9, 1.0) * smoothstep(0.015, 0.0, abs(dGates));

    vec3 col = mix(bgLaser, steel + gateBevel, gateMask);
    col = clamp(col, 0.0, 1.2);
    col = col / (1.0 + col * 0.3);

    gl_FragColor = vec4(col, 1.0);
}
