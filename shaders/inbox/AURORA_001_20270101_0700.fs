/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Undulating sheets of ethereal green and violet aurora borealis curtains ripple across the night sky with smooth turbulent fluid advection.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = pow(clamp(audioMid, 0.0, 1.0), 2.5);
    
    vec2 st = vec2(uv.x * uScale, uv.y * 0.2 + sin(uv.x * 3.0 + t) * 0.2);
    float curtain = sin(st.x + t) * cos(st.y - t * 0.5) * 0.5 + 0.5;
    curtain *= smoothstep(-uHeight, 0.5, uv.y);
    
    vec3 col = mix(vec3(0.0, 0.8, 0.4), vec3(0.5, 0.1, 0.9), curtain) * curtain * uIntensity * (1.0 + mid);
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
