/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Truchet dual-arc circuit pulses",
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
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float truchetLayer(vec2 uv, float scale, float loopT, float kick, out vec3 outCol) {
    vec2 p = uv * scale;
    vec2 id = floor(p);
    vec2 gv = fract(p);
    
    float rnd = hash21(id);
    if (rnd > 0.5) gv.x = 1.0 - gv.x;
    
    float d1 = length(gv) - 0.5;
    float d2 = length(gv - 1.0) - 0.5;
    float d = min(abs(d1), abs(d2));
    
    float angle = (abs(d1) < abs(d2)) ? atan(gv.y, gv.x) : atan(gv.y - 1.0, gv.x - 1.0);
    float pulse = sin(angle * 4.0 - loopT * 6.2831853 + rnd * 6.28);
    pulse = pow(max(pulse, 0.0), 6.0) * (1.0 + kick * 2.0);
    
    float aa = fwidth(d);
    float line = smoothstep(uLineWidth * 0.5 + aa, uLineWidth * 0.5 - aa, d);
    
    vec3 baseCol = mix(vec3(0.0, 0.5, 1.0), vec3(0.0, 1.0, 0.7), rnd);
    outCol = baseCol * line * 0.4 + vec3(1.0, 0.95, 0.7) * pulse * line;
    return line;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    vec3 col1 = vec3(0.0), col2 = vec3(0.0);
    truchetLayer(uv, uScale, loopT, kick, col1);
    truchetLayer(uv + vec2(0.35, 0.35), uScale * 0.5, loopT * 0.5, kick, col2);
    
    vec3 col = col1 + col2 * uMultiScale;
    col *= smoothstep(0.08, 0.25, length(uv));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
