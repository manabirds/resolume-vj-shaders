/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

vec3 truchetLayer(vec2 uv, float scale, float t, float width) {
    vec2 gv = fract(uv * scale) - 0.5;
    vec2 id = floor(uv * scale);
    float h = hash21(id);
    if (h > 0.5) gv.x = -gv.x;
    
    vec2 c1 = gv - vec2(0.5, 0.5);
    vec2 c2 = gv - vec2(-0.5, -0.5);
    float d1 = abs(length(c1) - 0.5);
    float d2 = abs(length(c2) - 0.5);
    float d = min(d1, d2);
    
    float a1 = atan(c1.y, c1.x);
    float a2 = atan(c2.y, c2.x);
    float pulse1 = sin(a1 * 4.0 - t * 4.0 + h * 6.28318);
    float pulse2 = sin(a2 * 4.0 - t * 4.0 + (1.0 - h) * 6.28318);
    float pulse = (d1 < d2) ? pulse1 : pulse2;
    pulse = clamp(pulse * 0.5 + 0.5, 0.0, 1.0);
    
    float core = smoothstep(width, 0.0, d);
    float glow = exp(-d * 22.0);
    vec3 baseCol = mix(vec3(0.0, 0.85, 1.0), vec3(0.9, 0.2, 1.0), sin(h * 6.28 + t) * 0.5 + 0.5);
    return (baseCol * core * 1.5 + baseCol * glow * 0.7) * (0.4 + 0.6 * pulse);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 1.5;
    
    vec3 col1 = truchetLayer(uv, uScale, t, uLineWidth);
    vec3 col2 = truchetLayer(uv + 0.33, uScale * 0.5, -t * 0.8, uLineWidth * 1.3);
    vec3 col = mix(col1, col2, uMultiScale * 0.45) + col1 * 0.8;
    col *= (1.0 + audioBoost);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
