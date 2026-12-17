/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "laserFan", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.7, 1.0] }
  ]
}*/
float sdHex(vec2 p, float r) {
    vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;

    float gates = 0.0;
    float numGates = floor(gateRepeat);
    for (float i = 0.0; i < 12.0; i += 1.0) {
        if (i >= numGates) break;
        float z = fract(i / numGates - t * 0.4);
        float scale = mix(4.0, 0.15, z);
        vec2 p = uv * scale;
        float d = abs(sdHex(p, 0.8)) - 0.03;
        float bright = (1.0 - z) * (0.015 / (abs(d) + 0.02));
        gates += bright;
    }

    vec2 luv = abs(uv);
    float fanAng = sin(t * 2.0) * 0.4 + 0.8;
    vec2 beamDir = normalize(vec2(cos(fanAng), sin(fanAng)));
    float dBeam = abs(dot(luv, vec2(-beamDir.y, beamDir.x))) - 0.003;
    float lasers = (0.005 / (abs(dBeam) + 0.008)) * laserFan;

    float kick = pow(sin(t * 4.0) * 0.5 + 0.5, 6.0) * (0.4 + audioBass * 0.8);
    float totalGlow = (gates + lasers) * (1.0 + kick) * glowIntensity;

    vec3 colA = primaryColor.rgb;
    vec3 colB = accentColor.rgb;
    vec3 neon = mix(colA, colB, sin(length(uv) * 6.0 - t * 3.0 + hueShift * 6.28) * 0.5 + 0.5);
    vec3 col = neon * totalGlow;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
