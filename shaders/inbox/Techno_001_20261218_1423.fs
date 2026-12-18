/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "ribDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.15, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

    float slide = sin(t) * 0.15;
    vec2 pLeft = uv - vec2(-gateWidth - slide, 0.0);
    vec2 pRight = uv - vec2(gateWidth + slide, 0.0);

    vec2 boxHalf = vec2(gateWidth, 0.85);
    float dL = sdBox(pLeft, boxHalf);
    float dR = sdBox(pRight, boxHalf);
    float dMonolith = min(dL, dR);

    float inGate = step(dMonolith, 0.0);
    float rim = smoothstep(0.015, 0.0, abs(dMonolith));

    vec3 lightPos = vec3(cos(t * 2.0) * 0.8, sin(t * 2.0) * 0.6, 0.7);
    vec3 surfaceP = vec3(uv, 0.0);
    vec3 L = normalize(lightPos - surfaceP);
    vec3 N = vec3(0.0, 0.0, 1.0);

    float ribs = cos(uv.y * ribDensity * 6.2831853) * 0.4 + 0.6;
    N.x = (pLeft.x > 0.0 ? -0.3 : 0.3) * inGate;
    N.y = sin(uv.y * ribDensity * 6.2831853) * 0.3 * inGate;
    N = normalize(N);

    float diff = max(dot(N, L), 0.0);
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    float spec = pow(max(dot(N, H), 0.0), metalRoughness) * 1.5;

    vec3 metalCol = vec3(0.12, 0.13, 0.15) + vec3(0.35, 0.37, 0.4) * (diff * ribs + spec);
    metalCol *= inGate;

    float seamDist = abs(uv.x);
    float centerLaser = exp(-seamDist * 80.0) * (1.0 + beat * 1.2 + audioHigh * 1.5);

    vec3 col = metalCol + laserColor.rgb * (rim * 1.5 + centerLaser * 1.2);
    col *= glowIntensity;

    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
