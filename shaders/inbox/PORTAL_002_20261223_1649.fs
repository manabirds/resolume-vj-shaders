/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite Polygonal Neon Portal [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdPoly(vec2 p, float r, float n) {
    float an = 6.2831853 / n;
    float a = atan(p.y, p.x) + an * 0.5;
    a = mod(a, an) - an * 0.5;
    return length(p) * cos(a) - r;
}

vec2 rot(vec2 p, float a) {
    float c = cos(a), s = sin(a);
    return vec2(p.x * c - p.y * s, p.x * s + p.y * c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float audioFlash = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);

    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float fProgress = fract(fi / 12.0 - t * 0.25);
        float scale = exp((1.0 - fProgress) * 3.2) * 0.05;
        float angle = fi * uTwist + t * 0.5;
        vec2 p = rot(uv, angle);
        float d = abs(sdPoly(p, scale, uSides));
        float glow = uFrameWidth / (d + 0.004);
        vec3 frameCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + fProgress + hueShift));
        col += frameCol * glow * fProgress * (1.0 + audioFlash * 1.5);
    }

    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
