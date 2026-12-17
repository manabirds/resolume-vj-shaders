/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Topographic Contour Lines Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float h2(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float vN(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(h2(i), h2(i + vec2(1.0, 0.0)), f.x), mix(h2(i + vec2(0.0, 1.0)), h2(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

    vec2 p = uv;
    p.y /= max(1.0 - p.y * uTilt, 0.2);
    p *= uScale;
    vec2 loopCirc = vec2(cos(t), sin(t)) * 0.4;

    float h = vN(p + loopCirc) * 0.6 + vN(p * 2.1 - loopCirc) * 0.4;
    float scaledH = h * uLevels;
    float line = abs(fract(scaledH) - 0.5) / max(fwidth(scaledH), 0.0001);
    float contour = 1.0 - smoothstep(0.0, 1.5, line);

    vec3 cCyan = vec3(0.1, 0.85, 1.0);
    vec3 cGold = vec3(1.0, 0.75, 0.2);
    vec3 col = mix(cCyan, cGold, smoothstep(0.3, 0.8, h)) * contour;
    col += cGold * contour * smoothstep(0.65, 0.9, h) * mid * 2.0;
    col *= smoothstep(1.3, 0.8, length(uv));

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
