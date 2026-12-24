/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Gielis Superformula Geometric Emblem. [Layer3 / Blend: Add or Screen]",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["SUPERFORM", "Source"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uLobes",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "uMorph",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLayers",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float aLow = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    float m = uLobes;
    float a = 1.0, b = 1.0;
    float n1 = 0.2, n2 = 1.7, n3 = 1.7;
    float phi = m * theta / 4.0;
    float rad = pow(pow(abs(cos(phi) / a), n2) + pow(abs(sin(phi) / b), n3), -1.0 / n1);
    
    vec3 col = vec3(0.0);
    for (float i = 0.0; i < 10.0; i++) {
        if (i >= uLayers) break;
        float targetR = rad * (0.3 + i * 0.15) * (1.0 + aLow * 0.2);
        float ring = smoothstep(0.015, 0.0, abs(r - targetR));
        vec3 ringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), i / uLayers);
        col += ring * ringCol * uGlow;
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
