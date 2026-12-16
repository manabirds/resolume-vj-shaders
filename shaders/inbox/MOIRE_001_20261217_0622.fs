/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    float audioMod = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    float dens = uDensity * (1.0 + audioMod * 0.5);
    
    float r = length(uv);
    float wave1 = sin(r * dens - t * 2.0);
    
    vec2 uvRot = rot(t * 0.3) * uv;
    float wave2 = sin(uvRot.x * dens + uvRot.y * dens);
    
    float interference = abs(wave1 + wave2) * 0.5;
    float v = abs(interference - uOffset);
    
    float beam = exp(-v * uSharpness);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * beam * 1.5;
    col += vec3(0.9, 0.1, 0.5) * beam * beam;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
