/*{ "ISFVSN": "2.0", "DESCRIPTION": "Live video feeds fracture through kaleidoscope folding and chromatic aberration.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlitchAmt", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAberration", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    p.x *= RENDERSIZE.x / RENDERSIZE.y;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(audioBass + uAudioBass, 0.0, 1.0), 2.5);
    
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float seg = 6.2831853 / uSegments;
    a = mod(a, seg);
    a = abs(a - seg * 0.5);
    
    p = vec2(cos(a), sin(a)) * r;
    p *= 1.0 + 0.15 * bass * sin(t);
    
    float glitchLine = step(0.95, fract(sin(uv.y * 40.0 + t * 5.0) * 43758.5453));
    p.x += glitchLine * uGlitchAmt * (fract(sin(t) * 43.0) - 0.5);
    
    vec2 uvCenter = p + 0.5;
    
    vec2 rUV = uvCenter + vec2(uAberration * (1.0 + bass), 0.0);
    vec2 gUV = uvCenter;
    vec2 bUV = uvCenter - vec2(uAberration * (1.0 + bass), 0.0);
    
    float red = IMG_NORM_PIXEL(inputImage, clamp(rUV, 0.0, 1.0)).r;
    float green = IMG_NORM_PIXEL(inputImage, clamp(gUV, 0.0, 1.0)).g;
    float blue = IMG_NORM_PIXEL(inputImage, clamp(bUV, 0.0, 1.0)).b;
    
    vec3 col = vec3(red, green, blue);
    col += vec3(glitchLine * 0.25);
    
    gl_FragColor = vec4(col, 1.0);
}
