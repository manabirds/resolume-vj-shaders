/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pseudo-3D topographic elevation contour overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise2D(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0, a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise2D(p);
        p = p * 2.05 + vec2(1.2, 0.7);
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    
    vec2 p3D = uv;
    p3D.y = p3D.y / (1.0 - p3D.y * uTilt);
    
    vec2 sampleCoord = p3D * uScale + tCircle * 0.6;
    float h = fbm(sampleCoord);
    
    float hScaled = h * uLevels;
    float lineFrac = abs(fract(hScaled) - 0.5);
    float lineW = max(fwidth(hScaled), 0.0001);
    float contourLine = clamp((0.08 - lineFrac) / lineW, 0.0, 1.0);
    
    float midReact = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    
    vec3 lowCol = vec3(0.0, 0.8, 0.9);
    vec3 highCol = vec3(1.0, 0.75, 0.2);
    vec3 col = mix(lowCol, highCol, h) * contourLine;
    col += highCol * contourLine * pow(h, 2.0) * midReact * 3.0;
    
    col *= smoothstep(0.05, 0.2, length(uv));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
