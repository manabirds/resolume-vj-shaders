/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float snoise(vec2 p) {
    return sin(p.x) * cos(p.y);
}

float ridged(vec2 p) {
    return 1.0 - abs(snoise(p));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    a = mod(a, 6.2831853 / uSymmetry);
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    vec2 tVec = vec2(cos(t), sin(t));
    float n = ridged(p + tVec);
    n += ridged(p * 2.0 - tVec) * 0.5;
    n = pow(n, uTightness);
    
    float audio = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    vec3 col = mix(vec3(0.2, 0.4, 1.0), vec3(1.0, 0.2, 0.8), sin(t + r) * 0.5 + 0.5);
    col *= n * (2.0 + audio * 3.0);
    
    col = (1.0 - exp(-col * 1.3)); // ACES tone mapping simulation
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
