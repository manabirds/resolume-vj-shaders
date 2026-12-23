/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids laser projection with vertex flares.",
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
      "MAX": 4.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.001,
      "MAX": 0.05
    },
    {
      "NAME": "uRotSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.05
    },
    {
      "NAME": "uVertexFlare",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 2.0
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
float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * uRotSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= uScale;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Analytical rotating wireframe approximation for Platonic solid
    float d = 1.0;
    float a1 = t;
    mat2 rot1 = mat2(cos(a1), sin(a1), -sin(a1), cos(a1));
    vec2 p1 = rot1 * uv;
    
    // Draw polygon loops representing projected faces
    for (int i = 0; i < 6; i++) {
        float ang = float(i) * 3.14159 / 3.0;
        vec2 v1 = vec2(cos(ang), sin(ang)) * (0.8 + audioKick * 0.2);
        vec2 v2 = vec2(cos(ang + 1.047), sin(ang + 1.047)) * (0.8 + audioKick * 0.2);
        d = min(d, sdSegment(p1, v1, v2));
    }
    
    vec3 col = vec3(0.0);
    float line = smoothstep(uLineWidth, 0.0, d);
    col += vec3(0.1, 0.7, 1.0) * line * (1.0 + audioKick);
    
    // Vertex flares
    float flare = uVertexFlare / (d + uGlow);
    col += vec3(0.8, 0.9, 1.0) * flare * 0.05;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
