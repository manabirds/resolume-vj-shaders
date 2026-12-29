/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Cinematic anamorphic light leaks and blooming bokeh discs fill the full frame for Layer 4 with warm color-temperature lens flares.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopP = mod(TIME * uSpeed * 0.15, 1.0);
    float t = loopP * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        vec2 center = vec2(sin(t * (fi + 1.0) * 0.5) * 0.4, cos(t * 0.3 + fi) * 0.3);
        vec2 d = uv - center;
        
        // Anamorphic horizontal streak
        d.x /= uStreakLength;
        float r = length(d);
        float streak = exp(-r * 5.0) * (0.5 + 0.5 * sin(t + fi));
        
        vec3 flareColor = mix(vec3(1.0, 0.6, 0.2), vec3(0.2, 0.6, 1.0), uWarmth);
        col += flareColor * streak * uGlow;
    }
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
