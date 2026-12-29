/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float beamSum = 0.0;
    for(float i = 0.0; i < 16.0; i++) {
        if(i >= uBeamCount) break;
        float angle = i * 0.785398 + sin(t * 0.5 + i) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, dir));
        float pos = fract(t * 0.2 + i * 0.12) * 2.0 - 1.0;
        float along = abs(dot(uv, vec2(-dir.y, dir.x)) - pos);
        float beam = exp(-d * uSharpness) * exp(-along * 2.0);
        beamSum += beam;
    }
    
    beamSum *= (1.0 + audio * 2.0);
    vec3 col = vec3(1.0, 0.3, 0.7) * beamSum;
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
