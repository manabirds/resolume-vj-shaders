/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "High-speed 3D perspective neon tunnel and laser fans.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * uScale;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioSnare = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float z = fract(1.0 / (r + 0.01) - t * 0.5);
    float gate = smoothstep(0.48, 0.5, abs(fract(z * 6.0) - 0.5));
    
    float laser = sin(a * 8.0 + t * 2.0) * 0.5 + 0.5;
    laser = pow(laser, 10.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * gate * uGlow * (1.0 + audioKick * 2.0);
    col += vec3(1.0, 0.0, 0.6) * laser * (r * 2.0) * (1.0 + audioSnare);
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
