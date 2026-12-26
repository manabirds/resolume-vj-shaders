/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Cinematic anamorphic light leaks and translucent hexagonal bokeh discs sweep across the frame with warm color temperature gradients.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * uSpeed * 0.4, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        vec2 center = vec2(sin(t * 0.5 + fi * 1.2) * 0.8, cos(t * 0.7 + fi * 0.9) * 0.5);
        vec2 d = uv - center;
        
        // Anamorphic streak stretching
        d.x *= (1.0 / uStreakLength);
        float dist = length(d);
        
        float flare = exp(-dist * 4.0) * uGlow;
        flare *= (1.0 + mid * 2.0);
        
        vec3 warmColor = mix(vec3(0.1, 0.5, 1.0), vec3(1.0, 0.6, 0.2), uWarmth + sin(fi) * 0.2);
        col += warmColor * flare;
    }
    
    // Tonemapping
    col = col / (col + vec3(1.0));
    
    gl_FragColor = vec4(col, 1.0);
}
