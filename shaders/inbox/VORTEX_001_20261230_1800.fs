/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A logarithmic spiral plasma vortex pulls luminous energetic filaments down toward an intense incandescent central sink.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float logR = log(max(r, 0.001));
    float spiralPhase = logR * uSpiral - theta * uArms + t;
    
    float n = sin(spiralPhase * 3.0 + t) * cos(logR * 5.0 - t);
    float plasma = pow(1.0 - abs(n), 2.5);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * plasma * uGlow;
    col += vec3(0.3, 0.1, 0.8) * (1.0 - smoothstep(0.0, 0.5, r));
    col += vec3(1.0, 0.7, 0.2) * (1.0 / (r * 8.0 + 0.1)) * (0.5 + 0.5 * audio);
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
