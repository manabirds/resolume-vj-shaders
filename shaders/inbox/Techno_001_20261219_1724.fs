/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Brutalist industrial metal blast gate overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 0.9 },
    { "NAME": "repetition", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.5);

    float slide = sin(loopT) * 0.18 * (1.0 + beat);
    vec2 pLeft = uv - vec2(-gateWidth - slide, 0.0);
    vec2 pRight = uv - vec2(gateWidth + slide, 0.0);

    float dLeft = sdBox(pLeft, vec2(0.4, 0.85));
    float dRight = sdBox(pRight, vec2(0.4, 0.85));
    float dGate = min(dLeft, dRight);

    float teeth = sin(uv.y * repetition * 3.14159) * 0.04;
    dGate += teeth;

    float eps = 0.003;
    float dX = (min(sdBox(pLeft + vec2(eps, 0.0), vec2(0.4, 0.85)), sdBox(pRight + vec2(eps, 0.0), vec2(0.4, 0.85))) - dGate) / eps;
    float dY = (min(sdBox(pLeft + vec2(0.0, eps), vec2(0.4, 0.85)), sdBox(pRight + vec2(0.0, eps), vec2(0.4, 0.85))) - dGate) / eps;
    vec3 N = normalize(vec3(dX, dY, 0.35));

    vec3 lightPos = vec3(sin(loopT * 2.0) * 0.6, cos(loopT * 2.0) * 0.6, 1.0);
    vec3 L = normalize(lightPos - vec3(uv, 0.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 32.0);
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);

    vec3 metal = vec3(0.12, 0.14, 0.16) * diff + vec3(0.9, 0.95, 1.0) * spec * 0.8;
    metal *= smoothstep(0.005, 0.0, dGate);

    float seamDist = abs(uv.x);
    float laser = (0.005 / (seamDist + 0.002)) * smoothstep(0.4, 0.0, abs(uv.y)) * laserGlow;
    vec3 laserCol = vec3(0.0, 0.8, 1.0) * laser * (1.0 + audioHigh * 2.0);

    vec3 col = metal + laserCol + vec3(0.0, 0.6, 1.0) * rim * smoothstep(0.01, 0.0, dGate);
    col = rotateHue(col, hueShift);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
