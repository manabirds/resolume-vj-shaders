/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.2831853 }, { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 100.0, "MIN": 20.0, "MAX": 300.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] } ] }*/
float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

float noise(float p) {
    float fl = floor(p);
    float fc = fract(p);
    return mix(hash(fl), hash(fl + 1.0), fc);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float gTime = t + audioBass * 0.5;
    float slice = floor(uv.y * scanlines + gTime * 10.0);
    float glitchVal = step(0.85, hash(slice + floor(t * 5.0))) * glitchIntensity;
    
    vec2 rUV = uv + vec2(glitchVal * 0.05 * tCircle.x, 0.0);
    vec2 gUV = uv;
    vec2 bUV = uv - vec2(glitchVal * 0.05 * tCircle.y, 0.0);
    
    float streamR = step(0.95, fract(rUV.x * 10.0 + rUV.y * 2.0 + t * 4.0));
    float streamG = step(0.92, fract(gUV.x * 15.0 - gUV.y * 3.0 - t * 3.0));
    float streamB = step(0.90, fract(bUV.x * 8.0 + bUV.y * 5.0 + t * 5.0));
    
    vec3 col = vec3(0.0);
    col += primaryColor.rgb * streamR * (1.0 + audioMed);
    col += secondaryColor.rgb * streamG * (1.0 + audioHigh);
    col += vec3(0.5, 1.0, 0.2) * streamB;
    
    float centerDist = length(uv);
    float vignette = max(0.0, 1.0 - centerDist * 1.2);
    col *= vignette;
    
    float scanlineVal = sin(uv.y * scanlines * 6.2831853 + t * 10.0) * 0.15 + 0.85;
    col *= scanlineVal;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
