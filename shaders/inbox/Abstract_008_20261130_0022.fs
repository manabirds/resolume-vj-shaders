/*{
  "DESCRIPTION": "Organic bioluminescent ferrofluid dynamics with luminous metallic sheen.",
  "CREDIT": "VJ Shader Studio",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidWarp", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "pulseRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }
  ]
}*/

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}
float fbm(vec2 p) {
    float v = 0.0; float a = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; ++i) { v += a * noise(p); p = rot * p * 2.0; a *= 0.5; }
    return v;
}
vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}
void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 uv = st * scale;
    float t = TIME * speed * 0.3;
    vec2 q = vec2(fbm(uv + vec2(0.0, t * 0.4)), fbm(uv + vec2(1.7, 9.2 - t * 0.3)));
    vec2 r = vec2(fbm(uv + q * fluidWarp + vec2(8.3, 2.8) + 0.1 * t), fbm(uv + q * fluidWarp + vec2(4.5, 1.2) - 0.15 * t));
    float h = fbm(uv + r * fluidWarp);
    float eps = 0.01;
    float h_x = fbm(uv + r * fluidWarp + vec2(eps, 0.0));
    float h_y = fbm(uv + r * fluidWarp + vec2(0.0, eps));
    vec3 normal = normalize(vec3((h - h_x) / eps, (h - h_y) / eps, 0.25));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    float diff = max(dot(normal, lightDir), 0.0);
    vec3 baseColor = palette(h + length(q) + hueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67) + vec3(hueShift));
    float glowPulse = (0.8 + 0.2 * sin(TIME * pulseRate * 2.0));
    float edgeGlow = pow(length(q * r), 1.5) * glowIntensity * glowPulse;
    vec3 ferroColor = mix(vec3(0.02, 0.03, 0.05), baseColor * diff, 1.0 - metallic * 0.5);
    vec3 finalCol = ferroColor + vec3(spec * metallic) + baseColor * edgeGlow * 1.8;
    float luma = dot(finalCol, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(finalCol, clamp(luma * 1.2, 0.0, 1.0));
}