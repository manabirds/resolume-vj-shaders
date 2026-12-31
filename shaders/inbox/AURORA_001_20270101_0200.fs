/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Undulating northern lights aurora curtains shimmer across the display.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 st = vec2(uv.x * uScale, uv.y * 0.2 + sin(uv.x * 2.0 + t) * uHeight);
    float wave = sin(st.x + sin(st.y + t) * 2.0);
    
    float curtain = smoothstep(-0.2, 0.8, wave) * smoothstep(0.8, -0.2, uv.y);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = mix(vec3(0.0, 0.8, 0.4), vec3(0.1, 0.3, 0.9), wave * 0.5 + 0.5);
    col *= curtain * uIntensity * (1.0 + audioBoost * 2.0);
    
    gl_FragColor = vec4(col, 1.0);
}
