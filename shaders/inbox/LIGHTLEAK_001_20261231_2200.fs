/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Anamorphic light streaks and translucent circular bokeh discs sweep horizontally across the frame, bathing the scene in warm chromatic lens flares.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 5; i++) {
        float fi = float(i);
        float nodeX = sin(t * (0.6 + fi * 0.2) + fi * 1.5) * 0.6;
        float nodeY = cos(t * (0.4 + fi * 0.15) + fi * 2.1) * 0.3 + 0.1 * fi - 0.2;
        
        vec2 p = uv - vec2(nodeX, nodeY);
        p.x *= (1.0 / uStreakLength);
        
        float dist = length(p);
        float streak = exp(-dist * 4.0 * (1.2 - fi * 0.1));
        float bokeh = smoothstep(0.25, 0.2, dist) * smoothstep(0.05, 0.15, dist);
        
        vec3 tint = mix(vec3(0.1, 0.7, 1.0), vec3(1.0, 0.6, 0.2), uWarmth + 0.1 * sin(fi));
        float intensity = (streak * 1.5 + bokeh * 0.8) * uGlow * (1.0 + 0.8 * audioBoost);
        
        col += tint * intensity;
    }
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
