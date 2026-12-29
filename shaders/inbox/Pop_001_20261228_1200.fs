/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Plump glossy candy hearts and crisp 5-point stars float in vibrant harmony with soft 3D rim lighting.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p.y += sin(t + p.x * 2.0) * 0.1 * (1.0 + bass);
    
    float r = length(p);
    float a = atan(p.y, p.x);
    float heart = pow(abs(p.x), 0.6) + abs(p.y) - 0.5;
    float shape = smoothstep(0.05, 0.0, abs(heart));
    
    vec3 col = vec3(1.0, 0.2, 0.5) * shape * uGlow;
    col += vec3(0.2, 0.8, 1.0) * smoothstep(0.4, 0.35, r);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
