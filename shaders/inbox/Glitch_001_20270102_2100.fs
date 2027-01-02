/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Aggressive chromatic aberration bands and jagged horizontal slice displacements shred neon cyber streams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uScanlines", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 100.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(audioHigh * uAudioGain, 0.0, 1.0), 2.5);
    
    float slice = step(0.95, sin(uv.y * uScanlines + t * 5.0));
    float offset = slice * 0.05 * uIntensity * (1.0 + audio);
    
    vec2 uvR = uv + vec2(offset + 0.015, 0.0);
    vec2 uvG = uv + vec2(offset, 0.0);
    vec2 uvB = uv + vec2(offset - 0.015, 0.0);
    
    float waveR = sin(uvR.y * 20.0 - t * 4.0);
    float waveG = cos(uvG.x * 20.0 + t * 3.0);
    float waveB = sin((uvB.x + uvB.y) * 15.0 - t * 6.0);
    
    vec3 col = vec3(
        smoothstep(0.4, 0.6, abs(waveR)),
        smoothstep(0.4, 0.6, abs(waveG)),
        smoothstep(0.4, 0.6, abs(waveB)
    );
    
    col *= (1.0 - slice * 0.5) * (1.0 + audio);
    gl_FragColor = vec4(col, 1.0);
}
