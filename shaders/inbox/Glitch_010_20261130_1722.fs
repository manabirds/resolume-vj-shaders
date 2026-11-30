/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchDensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaAb", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

vec3 renderPattern(vec2 uv, float t) {
    vec2 st = uv * gridScale;
    vec2 id = floor(st);
    
    float r = random(vec2(id.y, floor(t * 4.0)));
    float glitchTrigger = step(1.0 - glitchDensity * 0.7, random(vec2(id.y, floor(t * 8.0))));
    float offset = (r - 0.5) * glitchTrigger * 2.0;
    
    vec2 cellUV = fract(vec2(st.x + t * speed * (r - 0.5) * 4.0 + offset, st.y));
    
    float box = step(0.08, cellUV.x) * step(0.08, cellUV.y) * step(cellUV.x, 0.92) * step(cellUV.y, 0.92);
    float intensity = random(id + floor(t * 2.0)) * box;
    
    float stream = sin(uv.y * 20.0 + t * speed * 3.0 + random(vec2(id.x)) * 6.28) * 0.5 + 0.5;
    intensity += stream * pulse * box;
    
    float hue = fract(hueShift + id.x * 0.04 + id.y * 0.03 + t * 0.05);
    return hsv2rgb(vec3(hue, 0.8, clamp(intensity, 0.0, 1.2)));
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = TIME * speed;
    
    float abAmount = chromaAb * 0.015 * (0.5 + 0.5 * sin(t * 2.0));
    vec3 col;
    col.r = renderPattern(uv + vec2(abAmount, 0.0), t).r;
    col.g = renderPattern(uv, t).g;
    col.b = renderPattern(uv - vec2(abAmount, 0.0), t).b;
    
    float scanline = sin(uv.y * RENDERSIZE.y * 0.6) * 0.5 + 0.5;
    col *= mix(1.0, scanline, scanlines * 0.5);
    
    vec2 vUV = uv * (1.0 - uv.yx);
    float vig = vUV.x * vUV.y * 15.0;
    col *= clamp(pow(vig, 0.25), 0.0, 1.0);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, clamp(luma * 1.2, 0.0, 1.0));
}