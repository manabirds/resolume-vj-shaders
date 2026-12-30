/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Isolated islands of hexagonal Truchet tile arcs float diagonally across pitch darkness, carrying rapid bi-directional light pulses along seamlessly interlocking curved circuit paths.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "multiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec2 rotUv = uv * mat2(cos(t*0.1), -sin(t*0.1), sin(t*0.1), cos(t*0.1));
    
    vec2 st = rotUv * scale;
    vec2 gv = fract(st) - 0.5;
    vec2 id = floor(st);
    
    float h = hash21(id);
    if (h > 0.5) gv.x *= -1.0;
    
    float d1 = abs(length(gv - 0.5) - 0.5);
    float d2 = abs(length(gv + 0.5) - 0.5);
    float d = min(d1, d2);
    
    float audioBoost = shapeAudio(audioLow);
    float pulse = sin(d * 20.0 - TIME * speed * 4.0 + h * 6.283) * 0.5 + 0.5;
    pulse *= (1.0 + audioBoost * 2.0);
    
    float line = smoothstep(lineWidth, lineWidth - 0.02, d);
    vec3 col = vec3(0.1, 0.7, 1.0) * line * pulse;
    col += vec3(0.8, 0.2, 0.9) * line * (1.0 - pulse) * 0.5;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
