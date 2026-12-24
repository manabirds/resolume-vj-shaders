/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp sweeping laser scan beams and volumetric light streaks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float beams = floor(uBeamCount);
    vec3 col = vec3(0.0);
    
    for(float i = 0.0; i < 16.0; i++) {
        if(i >= beams) break;
        float angle = t + i * (6.28318 / beams) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        float dist = abs(dot(uv, dir));
        float beam = pow(max(0.0, 1.0 - dist * uSharpness), 3.0);
        
        vec3 beamCol = mix(vec3(1.0, 0.1, 0.4), vec3(0.1, 0.8, 1.0), i / beams);
        col += beamCol * beam * (1.0 + audioKick);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
