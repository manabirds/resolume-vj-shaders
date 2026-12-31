/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Razor-sharp laser scan beams sweep back and forth across the dark screen, leaving glowing volumetric light trails in their wake.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioVal = 0.22 + 0.14 * sin(t * 3.0);
    float beat = pow(clamp(max(uAudioLow, audioVal), 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) continue;
        float angle = float(i) * 0.7853 + sin(t + float(i)) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        float dist = abs(dot(uv, dir));
        float beam = exp(-dist * uSharpness * (1.0 + beat));
        
        vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), float(i) / 15.0);
        col += beamCol * beam;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
