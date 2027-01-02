/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Concentric circular ripples intersect with a rapidly rotating parallel line grid to spawn violent moire patterns.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = shapeAudio(audioBass + audioMed + uAudioFFT);
    
    float r = length(uv);
    float ang = atan(uv.y, uv.x);
    
    float cWave = sin(r * uDensity * 3.14159265 - t * 4.0 + audio * 3.0);
    
    float rot = t * 0.5;
    float cGrid = sin((uv.x * cos(rot) - uv.y * sin(rot)) * uDensity * 2.0 + uOffset);
    
    float pattern = abs(cWave * cGrid);
    float beam = exp(-pattern * uSharpness);
    
    vec3 col = vec3(beam * 1.2, beam * 1.5, beam * 2.0) * (1.0 + audio * 0.8);
    col = col / (1.0 + col);
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
