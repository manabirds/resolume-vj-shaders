/*{
  "DESCRIPTION": "Controlled digital glitch stream overlay with CRT scanlines and chromatic aberration for VJ performances.",
  "CREDIT": "VJ Shader Generator",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "scanline", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioPulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

float noise(vec2 st) {
    vec2 i = floor(st);
    vec2 f = fract(st);
    float a = random(i);
    float b = random(i + vec2(1.0, 0.0));
    float c = random(i + vec2(0.0, 1.0));
    float d = random(i + vec2(1.0, 1.0));
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(a, b, u.x) + (c - a) * u.y * (1.0 - u.x) + (d - b) * u.x * u.y;
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.5;

    vec2 grid = vec2(blockScale * 0.5, blockScale * 2.0);
    vec2 blockId = floor(uv * grid);
    
    float shiftTrigger = step(1.0 - glitchDensity * 0.7, random(vec2(blockId.y, floor(t * 8.0))));
    float xShift = (random(vec2(blockId.y, floor(t * 12.0))) - 0.5) * 0.3 * shiftTrigger;
    
    vec2 gUv = uv;
    gUv.x += xShift;

    float pulseScale = 1.0 + audioPulse * 0.4;
    vec2 pUv = gUv * pulseScale;
    
    float dist = length(uv);
    float mask = smoothstep(0.7, 0.2, dist);

    float n = noise(vec2(pUv.x * 2.0, pUv.y * 15.0 - t * 4.0));
    float linePattern = step(0.65 - glitchDensity * 0.2, n);
    
    float vertLines = step(0.92, fract(pUv.x * blockScale));
    linePattern = max(linePattern * 0.8, vertLines * linePattern);

    float split = aberration * 0.04 * (1.0 + audioPulse * 0.5);
    
    float rCol = linePattern * step(0.4, noise(vec2((pUv.x + split) * 2.0, pUv.y * 15.0 - t * 4.0)));
    float gCol = linePattern * step(0.4, noise(vec2(pUv.x * 2.0, pUv.y * 15.0 - t * 4.0)));
    float bCol = linePattern * step(0.4, noise(vec2((pUv.x - split) * 2.0, pUv.y * 15.0 - t * 4.0)));

    vec3 color = vec3(rCol, gCol, bCol);
    
    vec3 baseHsv = vec3(hueShift + color.r * 0.2, 0.8, max(color.r, max(color.g, color.b)));
    color = mix(color, hsv2rgb(baseHsv), 0.6);

    float scan = sin(gl_FragCoord.y * 0.8) * 0.5 + 0.5;
    color *= mix(1.0, scan, scanline);
    color *= mask;

    float alpha = clamp(max(color.r, max(color.g, color.b)) * 1.5, 0.0, 1.0);
    gl_FragColor = vec4(color, alpha);
}