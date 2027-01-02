/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stark polar concentric wave rings cross a slowly pivoting parallel laser grating over pitch-black space, carving razor-sharp high-contrast moire interference rosettes that race across the dark LED field.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    vec2 p1 = uv - vec2(uOffset * cos(t * 0.5), uOffset * sin(t * 0.3));
    float r1 = length(p1);
    float wave1 = sin(r1 * uDensity - t * 2.0 + audioMod * 3.0);
    
    float ang = t * 0.2;
    float c = cos(ang), s = sin(ang);
    mat2 rot = mat2(c, -s, s, c);
    vec2 p2 = rot * uv;
    float wave2 = sin(p2.x * uDensity * 0.8 + t);
    
    float interference = wave1 * wave2;
    float beam = exp(-abs(interference) * uSharpness);
    
    vec3 col = vec3(0.1, 0.8, 1.0) * beam * 1.5;
    col += vec3(0.8, 0.2, 0.9) * pow(beam, 2.0);
    
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
