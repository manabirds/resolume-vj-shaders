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
vec4 hexCoords(vec2 uv) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = uv - gv;
    return vec4(gv, id);
}

float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    vec4 hc = hexCoords(uv * uScale);
    float d = hexDist(hc.xy);
    float edge = abs(d - 0.48);
    float line = smoothstep(uEdgeWidth, 0.005, edge);
    float glow = exp(-edge * 28.0);
    
    float waveRad = sin(length(hc.zw) * 0.8 - t * 4.0);
    float waveDiag = sin(dot(hc.zw, vec2(0.5, 0.866)) * 0.9 - t * 4.0);
    float wave = mix(waveRad, waveDiag, uWaveMode) * 0.5 + 0.5;
    
    float audio = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    float pulse = wave + audio * 1.8;
    
    vec3 colA = vec3(0.0, 0.9, 1.0);
    vec3 colB = vec3(1.0, 0.15, 0.7);
    vec3 c = mix(colA, colB, wave) * (line * 1.5 + glow * 0.8) * pulse;
    
    float luma = max(c.r, max(c.g, c.b));
    c *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(c, alpha);
}
