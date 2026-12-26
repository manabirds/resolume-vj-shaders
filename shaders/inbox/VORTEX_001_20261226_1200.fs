/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A logarithmic spiral plasma vortex fills the entire frame with hypnotic swirling energy arms and high-contrast luminosity gradients.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float logR = log(max(r, 0.001));
    float spiralField = logR * uSpiral - theta * uArms + t;
    
    float noise = sin(spiralField * 3.0 + sin(r * 10.0 - t)) * 0.5 + 0.5;
    noise = pow(noise, 2.5) * uGlow;
    
    vec3 col = mix(vec3(0.0, 0.2, 0.6), vec3(0.0, 0.9, 1.0), noise);
    col += vec3(1.0, 0.4, 0.9) * smoothstep(0.7, 0.0, r) * noise * (1.0 + audioMod);
    
    col /= (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
