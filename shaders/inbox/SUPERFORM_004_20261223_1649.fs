/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous symmetrical Gielis Superformula emblem",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float rad = 1.0 / (pow(abs(cos(uLobes * theta * 0.25)), 1.0 + uMorph) + pow(abs(sin(uLobes * theta * 0.25)), 1.0));
    
    float d = abs(r - (rad + audioBoost * 0.3 + tCircle.x * 0.2));
    float line = d / max(fwidth(d), 1e-4);
    
    float pattern = smoothstep(0.8, 0.0, line);
    vec3 col = vec3(0.0, 0.7, 1.0) * pattern * uGlow;
    col += vec3(0.8, 0.2, 1.0) * smoothstep(0.5, 0.0, d) * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
