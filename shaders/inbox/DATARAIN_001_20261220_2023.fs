/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Procedural Data Rain",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Digital data rain overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(float n) {
    return fract(sin(n) * 43758.5453123);
}

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float audioFlicker = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 1.5;
    
    float colIndex = floor((uv.x + 1.0) * 0.5 * uColumns);
    float rnd = hash(colIndex);
    
    if (rnd > uDensity) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float fallSpeed = 0.5 + rnd * 0.8;
    float yOffset = fract(t * fallSpeed + rnd * 10.0);
    
    float y = uv.y * 0.5 + 0.5;
    float headY = 1.0 - yOffset;
    float distToHead = headY - y;
    
    if (distToHead < 0.0) distToHead += 1.0;
    
    float tail = smoothstep(uTailLength, 0.0, distToHead);
    float block = step(0.1, fract(y * 40.0 + rnd * 5.0)); // Discretize pixel dots
    
    float headIntensity = smoothstep(0.02, 0.0, distToHead);
    
    vec3 headColor = vec3(1.0); // Pure white head
    vec3 tailColor = mix(vec3(0.0, 0.9, 0.4), vec3(0.0, 0.4, 0.6), rnd); // Emerald to teal
    
    vec3 col = (headColor * headIntensity + tailColor * tail) * block * (1.0 + audioFlicker);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = hueShift(col, hueShift);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
