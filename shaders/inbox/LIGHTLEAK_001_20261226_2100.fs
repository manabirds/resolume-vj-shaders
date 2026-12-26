/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Stretched horizontal light streaks and translucent polychromatic bokeh discs drift slowly across the frame, bathing the visual field in shifting warm amber and cyan hues.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float mid = shapeAudio(uAudioMid);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        vec2 center = vec2(sin(t * 0.5 + fi) * 0.6, cos(t * 0.3 + fi * 1.5) * 0.3);
        vec2 p = uv - center;
        p.x *= uStreakLength;
        
        float dist = length(p);
        float streak = exp(-dist * 4.0) / (abs(p.y * 10.0) + 0.1);
        float bokeh = smoothstep(0.4, 0.0, dist);
        
        vec3 flareCol = mix(vec3(0.1, 0.6, 1.0), vec3(1.0, 0.6, 0.1), uWarmth + sin(fi) * 0.2);
        col += flareCol * (streak + bokeh * 0.5) * uGlow * (1.0 + mid);
    }
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
