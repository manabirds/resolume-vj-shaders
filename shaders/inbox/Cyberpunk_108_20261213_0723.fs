/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Mainstage EDM Neon Gates Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 18.0 },
    { "NAME": "beamGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float hexSDF(vec2 p, float r) {
    vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass) * pulse;

    float loopZ = fract(TIME * speed * 0.5);
    vec3 accumCol = vec3(0.0);

    for (float i = 1.0; i <= 14.0; i += 1.0) {
        if (i > gateCount) break;
        float z = i - loopZ;
        if (z <= 0.2) continue;

        float proj = 1.0 / z;
        float rotAng = z * tunnelTwist * 0.25 + sin(t) * 0.4;
        mat2 rot = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng));
        vec2 p = rot * (uv * z);

        float gateRadius = 0.85 + sin(z * 1.5 + t) * 0.15;
        float d = abs(hexSDF(p, gateRadius)) - 0.02;

        float thickness = 0.008 * (1.0 + beat * 0.8);
        float gateBeam = thickness / (max(d, 0.001) + thickness);
        gateBeam = pow(gateBeam, 1.4) * exp(-z * 0.15);

        vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(z * 0.8 + t) * 0.5 + 0.5);
        accumCol += gateBeam * gateCol;
    }

    float centerFlash = (0.01 / (length(uv) + 0.02)) * (0.2 + beat * 0.5);
    accumCol += centerFlash * primaryColor.rgb;

    accumCol *= beamGlow;
    gl_FragColor = vec4(clamp(accumCol, 0.0, 1.0), 1.0);
}
