/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Shimmering optical refraction webs weave bright chromatic dispersion patterns with reciprocal intensity falloffs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed * 0.5;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    for (int i = 0; i < 3; i++) {
        p += sin(p.yx + t + bass) * uWarp;
    }
    
    float d = length(sin(p) - cos(p));
    float cR = pow(1.0 / (abs(d - uDispersion) + 0.02), uGlow);
    float cG = pow(1.0 / (abs(d) + 0.02), uGlow);
    float cB = pow(1.0 / (abs(d + uDispersion) + 0.02), uGlow);
    
    vec3 col = vec3(cR, cG, cB) * 0.15;
    col = clamp((col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14), 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}
