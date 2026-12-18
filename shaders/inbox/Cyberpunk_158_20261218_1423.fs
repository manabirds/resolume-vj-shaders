/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserWidth", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.008, "MAX": 0.08 },
    { "NAME": "gateSpacing", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.8, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    vec3 k = vec3(-0.8660254, 0.5, 0.57735027);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float zSpeed = mod(TIME * speed * 2.0, gateSpacing * 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

    vec3 col = vec3(0.0);
    vec2 p = uv * tunnelFov;

    float xAbs = abs(uv.x);
    float fan1 = abs(uv.y - xAbs * 0.65 + 0.35);
    float fan2 = abs(uv.y + xAbs * 0.45 - 0.25);
    float laser = exp(-fan1 * (60.0 - 20.0 * audioHigh)) + exp(-fan2 * (50.0 - 15.0 * audioBass));
    col += accentColor.rgb * laser * 0.9;

    for(int i = 1; i <= 6; i++) {
        float gateZ = float(i) * gateSpacing - mod(zSpeed, gateSpacing);
        if (gateZ <= 0.1) continue;
        float scale = 1.0 / gateZ;
        vec2 gateP = p * gateZ;
        float d = abs(sdHexagon(gateP, 1.0 + 0.1 * sin(gateZ * 2.0)));
        float wire = smoothstep(laserWidth * gateZ, 0.0, d);
        float depthFade = clamp(1.0 - gateZ / (gateSpacing * 6.0), 0.0, 1.0);
        vec3 gateCol = mix(primaryColor.rgb, accentColor.rgb, fract(gateZ * 0.3));
        col += gateCol * wire * depthFade * (1.2 + beat * 0.8);
    }

    float centerFog = exp(-length(uv) * 3.5) * (0.4 + 0.6 * audioBass);
    col += mix(primaryColor.rgb, accentColor.rgb, 0.5) * centerFog;
    col *= glowIntensity;

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
