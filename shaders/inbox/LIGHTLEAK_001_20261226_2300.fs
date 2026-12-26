/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Warm golden horizontal streaks and hexagonal bokeh plates bleed across the camera perspective to evoke vintage cinematic optics.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    const int MAX_NODES = 5;
    for(int i=0; i<MAX_NODES; i++) {
        float fi = float(i);
        vec2 center = vec2(sin(t * 0.5 + fi * 1.5) * 0.5, cos(t * 0.3 + fi * 2.0) * 0.3);
        vec2 p = uv - center;
        
        p.x *= uStreakLength;
        float d = length(p);
        float bokeh = 1.0 / (d * d * 15.0 + 0.1);
        
        vec3 tint = mix(vec3(0.1, 0.6, 1.0), vec3(1.0, 0.7, 0.2), uWarmth + sin(fi)*0.2);
        col += tint * bokeh * uGlow;
    }
    
    col *= (1.0 + mid * 1.5);
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
