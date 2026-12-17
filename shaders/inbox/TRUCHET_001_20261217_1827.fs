/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing dual-arc Truchet circuit pattern overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

vec3 renderTruchet(vec2 uv, float scale, float t, float kick) {
    vec2 p = uv * scale;
    vec2 cell = floor(p);
    vec2 gv = fract(p) - 0.5;
    
    float h = hash(cell);
    if (h > 0.5) gv.x = -gv.x;
    
    vec2 arcCenter1 = gv - vec2(0.5, 0.5);
    vec2 arcCenter2 = gv - vec2(-0.5, -0.5);
    float d1 = length(arcCenter1) - 0.5;
    float d2 = length(arcCenter2) - 0.5;
    float d = min(abs(d1), abs(d2));
    
    float ang = (abs(d1) < abs(d2)) ? atan(arcCenter1.y, arcCenter1.x) : atan(arcCenter2.y, arcCenter2.x);
    float pulse = sin(ang * 4.0 + t * 4.0 + h * 6.28) * 0.5 + 0.5;
    pulse = pow(pulse, 4.0) * (1.0 + kick * 2.0);
    
    float line = exp(-abs(d) / uLineWidth * 2.5);
    vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.2, 0.8), h);
    return col * (line + pulse * line * 2.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    vec3 col = renderTruchet(uv, uScale, t, kick);
    if (uMultiScale > 0.01) {
        col += renderTruchet(uv + 0.35, uScale * 2.0, -t * 1.2, kick) * uMultiScale * 0.6;
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (col + vec3(1.0));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
