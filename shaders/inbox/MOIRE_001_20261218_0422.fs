/*{ "ISFVSN": "2.0", "CATEGORIES": [ "MOIRE" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.2, 8.0) * 0.785398;
    
    float audioVal = pow(clamp(uAudioFFT + audioTreble, 0.0, 1.0), 2.5);
    float dens = uDensity + audioVal * 15.0;
    
    float d = length(uv);
    float wave = sin(d * dens - t * 4.0 + phase * 6.2831853);
    
    float angle = t * 0.5;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 rotUV = rot * uv;
    float grid = sin(rotUV.x * dens + uOffset * 10.0) * sin(rotUV.y * dens - uOffset * 10.0);
    
    float interference = abs(wave * grid);
    float pattern = exp(-interference * uSharpness);
    
    vec3 baseColor = vec3(
        sin(hueShift * 6.28318) * 0.5 + 0.5,
        cos(hueShift * 6.28318) * 0.5 + 0.5,
        1.0
    );
    
    vec3 col = baseColor * pattern * (1.2 + audioVal);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
