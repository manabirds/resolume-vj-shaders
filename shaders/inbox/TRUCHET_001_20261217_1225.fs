/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "circuitColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.65, 1.0] },
    { "NAME": "pulseColor", "TYPE": "color", "DEFAULT": [1.0, 0.95, 0.3, 1.0] }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

vec2 truchetLayer(vec2 uv, float scale, float t, float beat) {
    vec2 p = uv * scale;
    vec2 id = floor(p);
    vec2 gv = fract(p) - 0.5;
    
    float rnd = hash21(id);
    if (rnd > 0.5) gv.x = -gv.x;
    
    // Distance to diagonal dual arcs
    vec2 corner1 = gv - vec2(0.5, 0.5);
    vec2 corner2 = gv - vec2(-0.5, -0.5);
    float d1 = abs(length(corner1) - 0.5);
    float d2 = abs(length(corner2) - 0.5);
    float d = min(d1, d2);
    
    // Angular coordinate along active arc for light pulses
    float a1 = atan(corner1.y, corner1.x);
    float a2 = atan(corner2.y, corner2.x);
    float ang = (d1 < d2) ? a1 : a2;
    
    float pulse = pow(max(sin(ang * 4.0 - t * 3.0 + rnd * 6.28), 0.0), 8.0) * (1.0 + beat);
    return vec2(d, pulse);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.8;
    
    // Layer 1 - primary grid
    vec2 res1 = truchetLayer(uv, uScale, t, beat);
    // Layer 2 - nested multiscale grid
    vec2 res2 = truchetLayer(uv + vec2(0.5 / uScale), uScale * 2.0, -t * 1.2, beat);
    
    float d = mix(res1.x, min(res1.x, res2.x), uMultiScale);
    float pulse = mix(res1.y, max(res1.y, res2.y), uMultiScale);
    
    float wire = smoothstep(uLineWidth, 0.0, d);
    float glow = exp(-d * (14.0 / (uLineWidth * 8.0 + 0.1))) * 0.6;
    
    vec3 col = circuitColor.rgb * (wire * 0.8 + glow);
    col += pulseColor.rgb * pulse * wire * 2.0;
    
    // Smoothstep black-floor clipping
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
