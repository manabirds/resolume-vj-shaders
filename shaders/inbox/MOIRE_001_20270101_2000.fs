/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Concentric wave rings rotate against a fine parallel line grid to produce hypnotic interference moiré patterns.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioMod = 1.0 + 0.4 * shapeAudio(uAudioFFT);
    float wave1 = sin(r * uDensity * audioMod - t * 2.0);
    
    float c = cos(t * 0.5);
    float s = sin(t * 0.5);
    mat2 rot = mat2(c, -s, s, c);
    vec2 rotUv = rot * uv;
    float wave2 = sin((rotUv.x + uOffset) * uDensity);
    
    float pattern = wave1 * wave2;
    float intensity = exp(-abs(pattern) * uSharpness);
    
    vec3 col = vec3(0.1, 0.8, 1.0) * intensity;
    col += vec3(0.8, 0.1, 0.5) * exp(-abs(wave1) * uSharpness * 0.5);
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
