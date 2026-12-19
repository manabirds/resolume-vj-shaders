/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float chladni(vec2 p, float a, float b, float n, float m) {
    float PI = 3.14159265;
    return a * sin(n * PI * p.x) * sin(m * PI * p.y) + b * sin(m * PI * p.x) * sin(n * PI * p.y);
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioSub + audioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    float a = cos(loopT);
    float b = sin(loopT);
    float n = uModeN + audioBoost * 0.5;
    float m = uModeM;

    float val = chladni(p, a, b, n, m);
    vec2 eps = vec2(0.002, 0.0);
    vec2 grad = vec2(
        chladni(p + eps.xy, a, b, n, m) - chladni(p - eps.xy, a, b, n, m),
        chladni(p + eps.yx, a, b, n, m) - chladni(p - eps.yx, a, b, n, m)
    ) / (2.0 * eps.x);

    float dist = abs(val) / max(length(grad), 0.0001);
    float line = smoothstep(uLineWidth, 0.0, dist);
    float glow = 0.004 / (dist + 0.005);

    float boundary = smoothstep(1.1, 0.8, length(p));
    vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.6), sin(dist * 30.0 + loopT) * 0.5 + 0.5);
    col = (col * line + vec3(0.2, 0.5, 1.0) * glow) * boundary;

    col = rotateHue(col, hueShift);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
