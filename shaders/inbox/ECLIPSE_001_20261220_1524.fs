/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Black Hole Eclipse Accretion Corona [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float horizon = smoothstep(uRadius, uRadius + 0.02, r);
    float coronaFalloff = exp(-abs(r - uRadius) * (uCorona - bass * 2.5));
    
    float swirlAngle = theta + uSwirl / max(r, 0.05) - t;
    vec2 polarUV = vec2(swirlAngle * 1.5, r * 8.0);
    float n = noise(polarUV) * 0.6 + noise(polarUV * 2.0 + t) * 0.4;
    
    vec3 colCyan = vec3(0.0, 0.85, 1.0);
    vec3 colGold = vec3(1.0, 0.75, 0.2);
    vec3 plasma = mix(colCyan, colGold, sin(swirlAngle * 2.0) * 0.5 + 0.5);
    plasma += vec3(0.9, 0.95, 1.0) * pow(n, 2.0);
    
    vec3 col = plasma * coronaFalloff * horizon * (1.2 + 0.8 * bass);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
