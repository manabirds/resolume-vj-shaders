/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Logarithmic spiral plasma vortex", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = max(length(uv), 0.001);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    
    float spiralField = log(r) * uSpiral - theta * uArms + t;
    float plasma = sin(spiralField) * 0.5 + 0.5;
    plasma = pow(plasma, 2.5);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float intensity = plasma * uGlow / (r + 0.5);
    intensity *= (1.0 + audioBoost * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.7, 1.0) * intensity;
    col += vec3(0.4, 0.1, 0.8) * intensity * 0.8;
    
    gl_FragColor = vec4(col, 1.0);
}
