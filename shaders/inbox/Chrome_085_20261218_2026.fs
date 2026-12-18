/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.85, 0.9, 1.0, 1.0] }
  ]
}*/
mat2 rot(float a) { float s = sin(a), c = cos(a); return mat2(c, -s, s, c); }

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = sin(dot(i, vec2(12.9898, 78.233)));
    float b = sin(dot(i + vec2(1.0, 0.0), vec2(12.9898, 78.233)));
    float c = sin(dot(i + vec2(0.0, 1.0), vec2(12.9898, 78.233)));
    float d = sin(dot(i + vec2(1.0, 1.0), vec2(12.9898, 78.233)));
    return mix(mix(fract(a * 43758.5453), fract(b * 43758.5453), f.x),
               mix(fract(c * 43758.5453), fract(d * 43758.5453), f.x), f.y);
}

float heightField(vec2 p, vec2 loopVec) {
    vec2 q = vec2(noise(p + loopVec), noise(p + loopVec.yx + 2.3));
    vec2 r = vec2(noise(p + 3.0 * q + vec2(1.7, 9.2) + loopVec), noise(p + 3.0 * q + vec2(8.3, 2.8) - loopVec));
    return noise(p + uWarp * r);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopVec = vec2(cos(t), sin(t)) * 0.8;
    
    vec2 p = uv * uScale;
    float h = heightField(p, loopVec);
    vec2 e = vec2(0.015, 0.0);
    float hx = heightField(p + e.xy, loopVec) - heightField(p - e.xy, loopVec);
    float hy = heightField(p + e.yx, loopVec) - heightField(p - e.yx, loopVec);
    vec3 n = normalize(vec3(-hx, -hy, 0.06 / max(uGloss, 0.01)));
    
    vec3 view = normalize(vec3(0.0, 0.0, 1.0));
    vec3 ref = reflect(-view, n);
    
    float fresnel = pow(1.0 - max(dot(n, view), 0.0), 3.0);
    vec3 lightDir = normalize(vec3(loopVec.x, loopVec.y, 0.8));
    float spec = pow(max(dot(ref, lightDir), 0.0), 24.0) * 1.8;
    
    vec3 rainbow = 0.5 + 0.5 * cos(6.28318 * (ref.y * 1.5 + hueShift + vec3(0.0, 0.33, 0.67)));
    vec3 chrome = primaryColor.rgb * (n.z * 0.5 + 0.5) + rainbow * fresnel * 1.5 + vec3(spec);
    chrome += pow(clamp(audioMed + audioBass, 0.0, 1.0), 2.0) * 0.3 * rainbow;
    
    gl_FragColor = vec4(chrome, 1.0);
}
