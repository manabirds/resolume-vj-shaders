/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Hexagonal Cyber Portal [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.45, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdRegular(vec2 p, float r, float n) {
    float an = 6.2831853 / n;
    float a = atan(p.y, p.x) + an * 0.5;
    a = mod(a, an) - an * 0.5;
    return length(p) * cos(a) - r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float audioFlash = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);

    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float progress = fract(fi / 12.0 - t * 0.3);
        float scale = exp((1.0 - progress) * 3.5) * 0.04;
        float ang = fi * uTwist + t * 0.4;
        float c = cos(ang), s = sin(ang);
        vec2 p = vec2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
        float d = abs(sdRegular(p, scale, uSides));
        float glow = uFrameWidth / (d + 0.0035);
        vec3 pCol = 0.5 + 0.5 * cos(vec3(0.2, 0.5, 0.8) * 6.2831853 + progress * 2.0 + hueShift * 6.2831853);
        col += pCol * glow * progress * (1.0 + audioFlash * 1.8);
    }

    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
