/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec2 s = vec2(1.0, 1.7320508);
    vec2 p = uv * uScale;
    vec2 a = mod(p, s) - 0.5 * s;
    vec2 b = mod(p - 0.5 * s, s) - 0.5 * s;
    vec2 cell = dot(a, a) < dot(b, b) ? a : b;
    vec2 cellId = p - cell;
    
    float d = 0.5 - hexDist(cell);
    float border = smoothstep(uEdgeWidth, 0.0, abs(d));
    
    float radWave = sin(length(cellId * 0.3) * 3.0 - t * 4.0);
    float diagWave = sin((cellId.x + cellId.y) * 0.4 - t * 4.0);
    float wave = mix(diagWave, radWave, uWaveMode) * 0.5 + 0.5;
    
    float pulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float cellFlash = sin(dot(cellId, vec2(12.7, 31.1))) * 0.5 + 0.5;
    cellFlash = pow(cellFlash, 4.0) * pulse * 2.0;
    
    vec3 c1 = vec3(0.0, 0.8, 1.0);
    vec3 c2 = vec3(1.0, 0.1, 0.6);
    vec3 borderCol = mix(c1, c2, wave) * (1.2 + wave * 1.5);
    
    vec3 col = borderCol * border;
    col += c1 * cellFlash * smoothstep(0.5, 0.0, length(cell));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
