/*{
  "DESCRIPTION": "Controlled digital glitch grid with chromatic aberration and data stream blocks.",
  "CREDIT": "VJ Shader Studio",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockSize", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaticAberration", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineOpacity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash12(vec2 p) {
    vec3 p3  = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

float noise12(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash12(i);
    float b = hash12(i + vec2(1.0, 0.0));
    float c = hash12(i + vec2(0.0, 1.0));
    float d = hash12(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

vec3 renderPattern(vec2 uv, float t) {
    vec2 gUV = uv * (4.0 + gridDensity * 12.0);
    vec2 id = floor(gUV);
    float rnd = hash12(id + floor(t * 3.0));
    float stepGlitch = step(1.0 - glitchIntensity * 0.4, rnd);
    uv.x += stepGlitch * (hash12(id + 1.0) - 0.5) * 0.2;
    float wave = sin(uv.y * (2.0 + pulse * 4.0) + t * 1.5) * 0.5 + 0.5;
    float blockVal = noise12(floor(uv * (8.0 * blockSize)) + t * 0.4);
    float pattern = smoothstep(0.25, 0.75, sin(blockVal * 12.0 + wave * 6.2831));
    pattern *= smoothstep(0.0, 0.15, length(uv));
    float h = fract(blockVal * 0.4 + hueShift + t * 0.04);
    return hsv2rgb(vec3(h, 0.8, pattern * (0.7 + pulse * 0.5)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    float ca = chromaticAberration * 0.025;
    vec3 colR = renderPattern(uv + vec2(ca, 0.0), t);
    vec3 colG = renderPattern(uv, t);
    vec3 colB = renderPattern(uv - vec2(ca, 0.0), t);
    vec3 col = vec3(colR.r, colG.g, colB.b);
    float scanline = sin(gl_FragCoord.y * 1.2) * 0.5 + 0.5;
    col *= mix(1.0, scanline, scanlineOpacity);
    vec2 st = gl_FragCoord.xy / RENDERSIZE.xy;
    col *= pow(16.0 * st.x * st.y * (1.0 - st.x) * (1.0 - st.y), 0.12);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, clamp(luma, 0.0, 1.0));
}