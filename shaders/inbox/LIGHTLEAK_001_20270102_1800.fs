/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Cinematic horizontal anamorphic light streaks and translucent hexagonal bokeh discs sweep across the camera lens with warm color grading.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    vec3 col = vec3(0.0);
    for(int i = 0; i < 4; i++) {
        float fi = float(i);
        vec2 center = vec2(sin(t + fi * 1.5) * 0.5, cos(t * 0.7 + fi * 2.0) * 0.3);
        float d = length(uv - center);
        float streak = 1.0 / (abs(uv.y - center.y) * 15.0 * uStreakLength + 0.1) * max(0.0, 1.0 - abs(uv.x - center.x) * 2.0);
        float bokeh = smoothstep(0.3, 0.0, d);
        col += (vec3(1.0, 0.6 + uWarmth * 0.4, 0.2) * streak + vec3(0.2, 0.8, 1.0) * bokeh) * uGlow;
    }
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
