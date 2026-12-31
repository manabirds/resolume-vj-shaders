/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged electrical discharges shoot outward from a central spherical nucleus.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = TIME * uSpeed + shapeAudio(uAudioHigh) * 3.0;
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) continue;
        float fi = float(i);
        float arcAngle = fi * (6.28318 / uArcCount) + sin(t + fi) * uTurbulence;
        float d = abs(mod(theta - arcAngle + 3.14159, 6.28318) - 3.14159) * r;
        float arc = 0.003 / max(d, 0.001);
        col += mix(vec3(0.2, 0.8, 1.0), vec3(0.9, 0.1, 0.8), fi / uArcCount) * arc * smoothstep(uRadius, 0.0, r);
    }
    col = acesApprox(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
