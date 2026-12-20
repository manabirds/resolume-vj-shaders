/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-Arc Truchet Circuit Wave Overlay [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float truchetPass(vec2 uv, float scale, float t, out float pulse) {
    vec2 gv = uv * scale;
    vec2 id = floor(gv);
    vec2 f = fract(gv);
    float rnd = hash(id);
    if (rnd > 0.5) f.x = 1.0 - f.x;
    
    float d1 = length(f) - 0.5;
    float d2 = length(f - 1.0) - 0.5;
    float d = min(abs(d1), abs(d2));
    
    float ang = (abs(d1) < abs(d2)) ? atan(f.y, f.x) : atan(1.0 - f.y, 1.0 - f.x);
    pulse = pow(0.5 + 0.5 * sin(ang * 4.0 + rnd * 6.28318 - t * 4.0), 8.0);
    return d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    float p1, p2;
    float d1 = truchetPass(uv, uScale, t, p1);
    float d2 = truchetPass(uv + 0.25, uScale * 2.0, t * 1.5, p2);
    
    float arc1 = smoothstep(uLineWidth, 0.005, d1);
    float arc2 = smoothstep(uLineWidth * 0.6, 0.003, d2) * uMultiScale;
    
    vec3 c1 = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 1.0, 1.0), p1) * (arc1 + p1 * arc1 * 2.0);
    vec3 c2 = mix(vec3(1.0, 0.1, 0.6), vec3(0.3, 1.0, 0.8), p2) * (arc2 + p2 * arc2 * 2.0);
    
    vec3 col = (c1 + c2) * (1.0 + kick * 1.5);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
